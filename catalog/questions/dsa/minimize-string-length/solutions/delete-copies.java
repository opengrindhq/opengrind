class Solution {
    public int minimizedStringLength(String s) {
        int i = 0;
        while (i < s.length()) {
            char letter = s.charAt(i);
            // Look for the nearest copy of this letter to the left.
            int j = i - 1;
            while (j >= 0 && s.charAt(j) != letter) {
                j--;
            }
            if (j >= 0) {
                s = s.substring(0, j) + s.substring(j + 1);  // delete it: position i now holds the next letter
            } else {
                i++;
            }
        }
        return s.length();
    }
}
