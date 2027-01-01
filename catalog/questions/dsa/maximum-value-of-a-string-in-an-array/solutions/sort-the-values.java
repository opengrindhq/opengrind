import java.util.Arrays;

class Solution {
    public int maximumValue(String[] strs) {
        int[] values = new int[strs.length];
        for (int i = 0; i < strs.length; i++) {
            String s = strs[i];
            boolean digitsOnly = s.matches("[0-9]+");
            int value = digitsOnly ? Integer.parseInt(s) : s.length();
            values[i] = value;
        }
        Arrays.sort(values);
        return values[values.length - 1];
    }
}
