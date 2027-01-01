class Solution {
    public int countPalindromesFrom(String s, int start, int minLen) {
        // A separator on each side of every letter, so odd and even lengths both have a middle.
        StringBuilder builder = new StringBuilder("#");
        for (char letter : s.toCharArray()) builder.append(letter).append('#');
        char[] text = builder.toString().toCharArray();
        int m = text.length;

        // radius[i]: how many steps out from i the two sides still match.
        int[] radius = new int[m];
        // The palindrome found so far that ends furthest right.
        int left = 0, right = 0;
        for (int i = 0; i < m; i++) {
            int known = 0;
            if (i < right) {
                int mirror = left + right - i;
                known = Math.min(right - i, radius[mirror]);
            }
            int low = i - known - 1, high = i + known + 1;
            while (low >= 0 && high < m && text[low] == text[high]) {
                low--;
                high++;
            }
            radius[i] = high - i - 1;
            if (high - 1 > right) {
                left = low + 1;
                right = high - 1;
            }
        }

        int n = s.length();
        int first = start - 1;
        int count = 0;
        for (int last = first + minLen - 1; last < n; last++) {
            int length = last - first + 1;
            int middle = first + last + 1;
            // The radius at a middle is also the length of the longest palindrome there.
            int reach = radius[middle];
            if (reach >= length) count++;
        }
        return count;
    }
}
