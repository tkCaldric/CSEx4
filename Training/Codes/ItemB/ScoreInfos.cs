namespace Training.Codes.ItemB
{
    public static class ScoreInfos
    {
        internal static int GetNumScores(Score[] scores)
        {
            return scores.Length;
        }

        internal static double GetAverage(Score[] scores)
        {
            if (scores.Length == 0)
                {
                    return 0;
                }

            int sum = 0;
            for (int counter = 0; counter < scores.Length; counter++)
            {
                sum += scores[counter].StudentScore;
            }

            return (double)sum / scores.Length;
        }

        internal static int GetNumberAListers(Score[] scores)
        {
            int count = 0;

            for (int counter = 0; counter < scores.Length; counter++)
            {
                if (scores[counter].StudentScore >= 90)
                {
                    count++;
                }
            }

            return count;
        }

        internal static string[] GetFailingStudentList(Score[] scores)
        {
            int count = 0;
            for (int counter = 0; counter < scores.Length; counter++)
            {
                if (scores[counter].StudentScore < 70)
                {
                    count++;
                }
            }

            string[] failing = new string[count];
            int index = 0;

            for (int counter = 0; counter < scores.Length; counter++)
            {
                if (scores[counter].StudentScore < 70)
                {
                    failing[index] =
                        scores[counter].FirstName + " " + scores[counter].LastName;
                    index++;
                }
            }

            return failing;
        }

        internal static void PrintPassingStudents(Score[] scores)
        {
            for (int counter = 0; counter < scores.Length; counter++)
            {
                if (scores[counter].StudentScore >= 70)
                {
                    Console.WriteLine(
                        scores[counter].FirstName + " " + scores[counter].LastName
                    );
                }
            }
        }

        internal static string[] GetStudentRecords(Score[] scores)
        {
            Score[] temp = new Score[scores.Length];
            for (int counter = 0; counter < scores.Length; counter++)
            {
                temp[counter] = scores[counter];
            }

            for (int counter = 0; counter < temp.Length - 1; counter++)
            {
                for (int counter2 = 0; counter2 < temp.Length - 1; counter2++)
                {
                    if (temp[counter2].StudentScore > temp[counter2 + 1].StudentScore)
                    {
                        Score swap = temp[counter2];
                        temp[counter2] = temp[counter2 + 1];
                        temp[counter2 + 1] = swap;
                    }
                }
            }

            string[] records = new string[temp.Length];
            for (int counter = 0; counter < temp.Length; counter++)
            {
                records[counter] =
                    temp[counter].FirstName + " " +
                    temp[counter].LastName + " - " +
                    temp[counter].StudentScore;
            }

            return records;
        }
    }
}
