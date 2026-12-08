class Solution {
    public String clearDigits(String s) {
        StringBuilder standing = new StringBuilder();
        for (char ch : s.toCharArray()) {
            if (Character.isDigit(ch)) {
                standing.deleteCharAt(standing.length() - 1);
            } else {
                standing.append(ch);
            }
        }
        return standing.toString();
    }
}
