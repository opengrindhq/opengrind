class Solution {
    public boolean areNumbersAscending(String s) {
        String[] tokens = s.split(" ");
        int previous = -1;  // smaller than every number, so the first one always passes
        for (String token : tokens) {
            boolean isNumber = Character.isDigit(token.charAt(0));
            if (isNumber) {
                int value = Integer.parseInt(token);
                if (value <= previous) return false;
                previous = value;
            }
        }
        return true;
    }
}
