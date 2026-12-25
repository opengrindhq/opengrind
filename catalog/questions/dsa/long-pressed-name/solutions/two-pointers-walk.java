class Solution {
    public boolean isLongPressedName(String name, String typed) {
        int i = 0;
        for (int j = 0; j < typed.length(); j++) {
            char letter = typed.charAt(j);
            boolean repeats = j > 0 && typed.charAt(j - 1) == letter;
            if (i < name.length() && name.charAt(i) == letter) {
                i++;
            } else if (!repeats) {
                return false;
            }
        }
        return i == name.length();
    }
}
