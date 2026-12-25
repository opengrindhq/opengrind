class Solution {
    public int countPalindromicSubsequence(String s) {
        int total = 0;
        for (char end = 'a'; end <= 'z'; end++) {
            for (char middle = 'a'; middle <= 'z'; middle++) {
                char[] target = {end, middle, end};
                // Read the word once, matching the target letters in order.
                int matched = 0;
                for (int i = 0; i < s.length(); i++) {
                    if (s.charAt(i) == target[matched]) {
                        matched++;
                        if (matched == 3) break;
                    }
                }
                if (matched == 3) total++;
            }
        }
        return total;
    }
}
