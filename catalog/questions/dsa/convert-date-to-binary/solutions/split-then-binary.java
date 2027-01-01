class Solution {
    public String convertDateToBinary(String date) {
        StringBuilder answer = new StringBuilder();
        for (String part : date.split("-")) {
            int rest = Integer.parseInt(part);
            StringBuilder digits = new StringBuilder();  // the last digit comes first
            while (rest > 0) {
                int bit = rest % 2;  // 1 when one is left over after making pairs
                digits.append(bit);
                rest /= 2;  // the pairs, to be paired in their turn
            }
            if (answer.length() > 0) {
                answer.append('-');
            }
            answer.append(digits.reverse());
        }
        return answer.toString();
    }
}
