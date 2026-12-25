class Solution {
    public String largestGoodInteger(String num) {
        String best = "";
        for (int i = 0; i + 2 < num.length(); i++) {
            String block = num.substring(i, i + 3);
            if (num.charAt(i) == num.charAt(i + 1) && num.charAt(i) == num.charAt(i + 2) && block.compareTo(best) > 0) {
                best = block;
            }
        }
        return best;
    }
}
