class Solution {
    public List<String> splitMessage(String message, int limit) {
        int total = message.length();
        int digitSum = 0;  // digits in the piece numbers 1 to k - 1
        for (int k = 1; k <= total; k++) {
            if (k > 1) digitSum += String.valueOf(k - 1).length();
            int widthK = String.valueOf(k).length();
            // Piece i carries the tag "<i/k>", which is 3 + digits(i) + digits(k) characters.
            // Pieces 1 to k - 1 are exactly full, so the widest tag, piece k - 1's, must leave room for a letter.
            if (k > 1 && limit - 3 - widthK - String.valueOf(k - 1).length() < 1) continue;
            int fullLetters = (k - 1) * (limit - 3 - widthK) - digitSum;
            int lastRoom = limit - 3 - 2 * widthK;
            int capacity = fullLetters + lastRoom;
            // The last piece must get at least one letter, and no more than it has room for.
            if (fullLetters < total && total <= capacity) {
                List<String> pieces = new ArrayList<>();
                int start = 0;
                for (int i = 1; i < k; i++) {
                    int size = limit - 3 - widthK - String.valueOf(i).length();
                    String letters = message.substring(start, start + size);
                    pieces.add(letters + "<" + i + "/" + k + ">");
                    start += size;
                }
                pieces.add(message.substring(start) + "<" + k + "/" + k + ">");
                return pieces;
            }
        }
        return new ArrayList<>();
    }
}
