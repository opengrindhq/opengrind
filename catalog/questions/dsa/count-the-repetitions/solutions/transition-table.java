class Solution {
    public int getMaxRepetitions(String s1, int n1, String s2, int n2) {
        int len2 = s2.length();
        // A place is the index in s2 of the letter needed next. For each place a copy of s1 can start at:
        // the place it ends at, and how many whole s2 it finishes.
        int[] nextPos = new int[len2];
        int[] completed = new int[len2];
        for (int start = 0; start < len2; start++) {
            int pos = start, count = 0;
            for (int i = 0; i < s1.length(); i++) {
                char ch = s1.charAt(i), needed = s2.charAt(pos);
                if (ch == needed) {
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
        int place = 0;
        for (int copy = 1; copy <= n1; copy++) {
            int gained = completed[place];
            total += gained;
            place = nextPos[place];
        }
        return (int) (total / n2);
    }
}
