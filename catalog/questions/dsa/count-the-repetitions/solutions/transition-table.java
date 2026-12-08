class Solution {
    public int getMaxRepetitions(String s1, int n1, String s2, int n2) {
        int len2 = s2.length();
        int[] nextPos = new int[len2];
        int[] completed = new int[len2];
        for (int start = 0; start < len2; start++) {
            int pos = start, count = 0;
            for (int i = 0; i < s1.length(); i++) {
                if (s1.charAt(i) == s2.charAt(pos)) {
                    pos++;
                    if (pos == len2) {
                        pos = 0;
                        count++;
                    }
                }
            }
            nextPos[start] = pos;
            completed[start] = count;
        }
        long total = 0;
        int pos = 0;
        for (int i = 0; i < n1; i++) {
            total += completed[pos];
            pos = nextPos[pos];
        }
        return (int) (total / n2);
    }
}
