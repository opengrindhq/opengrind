class Solution {
    public int uniqueLetterString(String s) {
        int n = s.length();
        long total = 0;
        for (int i = 0; i < n; i++) {
            int[] counts = new int[26];
            int unique = 0;
            for (int j = i; j < n; j++) {
                int c = s.charAt(j) - 'A';
                counts[c]++;
                if (counts[c] == 1) unique++;
                else if (counts[c] == 2) unique--;
                total += unique;
            }
        }
        return (int) total;
    }
}
