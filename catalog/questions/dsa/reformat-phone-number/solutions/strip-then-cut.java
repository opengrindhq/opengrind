class Solution {
    public String reformatNumber(String number) {
        StringBuilder sb = new StringBuilder();
        for (char ch : number.toCharArray()) {
            if (Character.isDigit(ch)) sb.append(ch);
        }
        String digits = sb.toString();
        List<String> blocks = new ArrayList<>();
        while (digits.length() > 4) {
            blocks.add(digits.substring(0, 3));
            digits = digits.substring(3);
        }
        if (digits.length() == 4) {
            // Two pairs, so no block is left with a single digit.
            blocks.add(digits.substring(0, 2));
            blocks.add(digits.substring(2));
        } else {
            blocks.add(digits);
        }
        return String.join("-", blocks);
    }
}
