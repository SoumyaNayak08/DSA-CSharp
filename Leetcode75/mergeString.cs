public class Solution
{
    public string mergeString(string word1, string word2)
    {
        int i = 0, j = 0;

        StringBuilder res = new StringBuilder();

        while (i < word1.Length && j < word2.Length)
        {
            res.Append(word1[i]);
            res.Append(word2[j]);

            i++;
            j++;
        }

        while (i < word1.Length)
        {
            res.Append(word1[i]);
            i++;
        }

        while (j < word2.Length)
        {
            res.Append(word2[j]);
            j++;
        }
        return res.ToString();
    }
}