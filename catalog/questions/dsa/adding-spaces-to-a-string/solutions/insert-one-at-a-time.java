class Solution {
    public String addSpaces(String s, int[] spaces) {
        String result = s;
        for (int offset = 0; offset < spaces.length; offset++) {
            int position = spaces[offset];
            // Each earlier space made the string one longer, so the position moves right by that many.
            int at = position + offset;
            result = result.substring(0, at) + " " + result.substring(at);
        }
        return result;
    }
}
