class Solution {
    public int minTimeToRestore(String word, int k) {
        int n = word.length();
        int[] fail = new int[n];
        for (int i = 1; i < n; i++) {
            int j = fail[i - 1];
            while (j > 0 && word.charAt(i) != word.charAt(j)) {
                j = fail[j - 1];
            }
            if (word.charAt(i) == word.charAt(j)) {
                j++;
            }
            fail[i] = j;
        }
        int overlap = fail[n - 1];
        while (overlap > 0) {
            if ((n - overlap) % k == 0) {
                return (n - overlap) / k;
            }
            overlap = fail[overlap - 1];
        }
        return (n + k - 1) / k;
    }
}
