class Solution {
    public String convertDateToBinary(String date) {
        int[] places = {2048, 1024, 512, 256, 128, 64, 32, 16, 8, 4, 2, 1};
        StringBuilder answer = new StringBuilder();
        for (String part : date.split("-")) {
            int rest = Integer.parseInt(part);
            StringBuilder digits = new StringBuilder();
            for (int place : places) {
                if (rest >= place) {
                    digits.append('1');
                    rest -= place;
                } else {
                    digits.append('0');
                }
            }
            int zeros = digits.indexOf("1");  // how many zeros stand in front
            if (answer.length() > 0) {
                answer.append('-');
            }
            answer.append(digits.substring(zeros));
        }
        return answer.toString();
    }
}
