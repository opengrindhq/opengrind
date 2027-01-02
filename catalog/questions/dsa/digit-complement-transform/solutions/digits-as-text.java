class Solution {
    public int digitComplement(int n) {
        String text = String.valueOf(n);
        StringBuilder newDigits = new StringBuilder();
        for (char ch : text.toCharArray()) {
            int digit = ch - '0';
            int mapped = 9 - digit;
            newDigits.append(mapped);
        }
        return Integer.parseInt(newDigits.toString());
    }
}
