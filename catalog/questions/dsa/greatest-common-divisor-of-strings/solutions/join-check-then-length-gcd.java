class Solution {
    public String gcdOfStrings(String str1, String str2) {
        String forward = str1 + str2;
        String backward = str2 + str1;
        if (!forward.equals(backward)) {
            return "";
        }
        int a = str1.length(), b = str2.length();
        while (b != 0) {
            int left = a % b;
            a = b;
            b = left;
        }
        return str1.substring(0, a);
    }
}
