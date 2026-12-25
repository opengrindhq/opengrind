class Solution {
    public boolean canMakeSubsequence(String str1, String str2) {
        int j = 0;
        for (int i = 0; i < str1.length() && j < str2.length(); i++) {
            char c = str1.charAt(i);
            char bumped = c == 'z' ? 'a' : (char) (c + 1);
            char want = str2.charAt(j);
            if (want == c || want == bumped) j++;
        }
        return j == str2.length();
    }
}
