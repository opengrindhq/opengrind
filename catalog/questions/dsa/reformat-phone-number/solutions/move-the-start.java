class Solution {
    public String reformatNumber(String number) {
        StringBuilder sb = new StringBuilder();
        for (char ch : number.toCharArray()) {
            if (Character.isDigit(ch)) sb.append(ch);
        }
        String digits = sb.toString();
        List<String> blocks = new ArrayList<>();
        int start = 0;
        while (start < digits.length()) {
            int left = digits.length() - start; // digits not yet in a block
            int size = Math.min(3, left);
            if (left == 4) {
                size = 2; // a block of three would leave one digit alone
            }
            String block = digits.substring(start, start + size);
            blocks.add(block);
            start += size;
        }
        return String.join("-", blocks);
    }
}
