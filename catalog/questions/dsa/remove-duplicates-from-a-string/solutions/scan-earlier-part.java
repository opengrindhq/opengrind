class Solution {
    public String removeDuplicates(String s) {
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            int j = 0;
            while (j < i && s.charAt(j) != ch) {
                j++;
            }
            if (j == i) {
                out.append(ch);
            }
        }
        return out.toString();
    }
}
