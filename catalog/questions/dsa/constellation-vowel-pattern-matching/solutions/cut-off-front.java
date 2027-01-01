class Solution {
    public String vowelGalaxies(char[][] universe) {
        Map<String, String> letters = Map.of(".*./***/*.*", "A", "***/**./***", "E", "***/.*./***", "I", "***/*.*/***", "O", "*.*/*.*/***", "U");
        char[][] rest = new char[3][];
        for (int r = 0; r < 3; r++) rest[r] = universe[r].clone();
        StringBuilder answer = new StringBuilder();
        boolean gap = false;
        while (rest[0].length > 0) {
            int width = rest[0][0] == '#' ? 1 : 3;
            String[] piece = new String[3];
            for (int r = 0; r < 3; r++) {
                piece[r] = new String(rest[r], 0, width);
                rest[r] = Arrays.copyOfRange(rest[r], width, rest[r].length);
            }
            if (width == 1) {
                gap = true;
            } else {
                if (gap && answer.length() > 0) answer.append('#');
                gap = false;
                String key = String.join("/", piece);
                answer.append(letters.get(key));
            }
        }
        return answer.toString();
    }
}
