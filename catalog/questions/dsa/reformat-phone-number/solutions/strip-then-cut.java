class Solution {
    public String reformatNumber(String number) {
        StringBuilder sb = new StringBuilder();
        for (char ch : number.toCharArray()) {
            if (Character.isDigit(ch)) sb.append(ch);
        }
        List<String> blocks = new ArrayList<>();
        String digits = sb.toString();
        while (digits.length() > 4) {
            String block = digits.substring(0, 3);
            blocks.add(block);
            digits = digits.substring(3); // everything after the block is copied into a new string
        }
        if (digits.length() == 4) {
            // Two pairs, so no block is left with a single digit.
            blocks.add(digits.substring(0, 2));
            blocks.add(digits.substring(2));
        } else {
            blocks.add(digits);
        }
        String answer = String.join("-", blocks);
        return answer;
    }
}
