class Solution {
    private static final String[][] SHAPE = {{"{"}, {"\"status\""}, {":"}, {"\"success\"", "\"failed\""}, {"}"}};

    private static String skipBlanks(String text) {
        int start = 0;
        while (start < text.length() && " \t\r\n".indexOf(text.charAt(start)) >= 0) {
            start++;
        }
        return text.substring(start);
    }

    public int[] countDeployments(String[] entries) {
        int[] counts = new int[3];
        for (String entry : entries) {
            String rest = entry;
            String word = "";
            int read = 0;
            for (String[] options : SHAPE) {
                rest = skipBlanks(rest);
                String piece = "";
                for (String option : options) {
                    if (rest.startsWith(option)) {
                        piece = option;
                    }
                }
                if (piece.isEmpty()) {
                    break;
                }
                rest = rest.substring(piece.length());
                read++;
                if (options.length > 1) {
                    word = piece;
                }
            }
            if (read < SHAPE.length || !skipBlanks(rest).isEmpty()) {
                counts[2]++;
            } else if (word.equals("\"success\"")) {
                counts[0]++;
            } else {
                counts[1]++;
            }
        }
        return counts;
    }
}
