class Solution {
    public boolean areNumbersAscending(String s) {
        int previous = -1;
        for (String token : s.split(" ")) {
            if (Character.isDigit(token.charAt(0))) {
                int value = Integer.parseInt(token);
                if (value <= previous) return false;
                previous = value;
            }
        }
        return true;
    }
}
