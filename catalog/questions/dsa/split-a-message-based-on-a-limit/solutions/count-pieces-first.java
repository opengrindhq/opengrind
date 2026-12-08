class Solution {
    public List<String> splitMessage(String message, int limit) {
        int total = message.length();
        int digitSum = 0;  // digits in the piece numbers 1 to k - 1
        for (int k = 1; k <= total; k++) {
            if (k > 1) digitSum += String.valueOf(k - 1).length();
            int widthK = String.valueOf(k).length();
            if (k > 1 && limit - 3 - widthK - String.valueOf(k - 1).length() < 1) continue;
            int fullLetters = (k - 1) * (limit - 3 - widthK) - digitSum;
            int lastLetters = total - fullLetters;
            if (lastLetters >= 1 && lastLetters <= limit - 3 - 2 * widthK) {
                List<String> pieces = new ArrayList<>();
                int start = 0;
                for (int i = 1; i < k; i++) {
                    int size = limit - 3 - widthK - String.valueOf(i).length();
                    pieces.add(message.substring(start, start + size) + "<" + i + "/" + k + ">");
                    start += size;
                }
                pieces.add(message.substring(start) + "<" + k + "/" + k + ">");
                return pieces;
            }
        }
        return new ArrayList<>();
    }
}
