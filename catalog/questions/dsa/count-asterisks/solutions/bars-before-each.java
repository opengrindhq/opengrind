class Solution {
    public int countAsterisks(String s) {
        int count = 0;
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            if (ch == '*') {
                int bars = 0;
                for (int j = 0; j < i; j++) {
                    if (s.charAt(j) == '|') {
                        bars++;
                    }
                }
                // An even number of bars means every pair that opened has closed.
                if (bars % 2 == 0) {
                    count++;
                }
            }
        }
        return count;
    }
}
