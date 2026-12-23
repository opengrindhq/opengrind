class Solution {
    public boolean isSubsequence(String s, String t) {
        // i: how many letters of s are found, so s.charAt(i) is the letter needed next.
        int i = 0;
        // Once all of s is found, the rest of t doesn't matter, so the loop can stop.
        for (int j = 0; j < t.length() && i < s.length(); j++) {
            char c = t.charAt(j);
            if (s.charAt(i) == c) i++;
        }
        return i == s.length();
    }
}
