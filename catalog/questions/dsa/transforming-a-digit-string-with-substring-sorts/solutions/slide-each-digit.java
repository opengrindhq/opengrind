class Solution {
    public boolean isTransformable(String s, String t) {
        StringBuilder row = new StringBuilder(s);
        for (int i = 0; i < t.length(); i++) {
            char digit = t.charAt(i);
            int j = i;
            while (j < row.length() && row.charAt(j) > digit) j++;
            if (j == row.length() || row.charAt(j) != digit) return false;
            row.deleteCharAt(j);
            row.insert(i, digit);
        }
        return true;
    }
}
