class Solution {
    public int maxLength(String[] strings) {
        int best = 0;  // no string is shorter than an empty one
        for (String s : strings) {
            int length = s.length();
            if (length > best) {
                best = length;
            }
        }
        return best;
    }
}
