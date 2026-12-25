class Solution {
    public String restoreString(String s, int[] indices) {
        char[] out = new char[s.length()];
        for (int i = 0; i < s.length(); i++) {
            char letter = s.charAt(i);
            int position = indices[i];
            out[position] = letter;
        }
        return new String(out);
    }
}
