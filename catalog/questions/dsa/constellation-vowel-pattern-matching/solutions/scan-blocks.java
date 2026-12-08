class Solution {
    public String vowelGalaxies(char[][] universe) {
        Map<String, String> letters = Map.of(".*./***/*.*", "A", "***/**./***", "E", "***/.*./***", "I", "***/*.*/***", "O", "*.*/*.*/***", "U");
        int n = universe[0].length;
        List<String> groups = new ArrayList<>();
        StringBuilder current = new StringBuilder();
        int c = 0;
        while (c < n) {
            if (universe[0][c] == '#') {
                if (current.length() > 0) {
                    groups.add(current.toString());
                    current.setLength(0);
                }
                c++;
            } else {
                StringBuilder key = new StringBuilder();
                for (int r = 0; r < 3; r++) {
                    key.append(universe[r], c, 3);
                    if (r < 2) key.append('/');
                }
                current.append(letters.get(key.toString()));
                c += 3;
            }
        }
        if (current.length() > 0) groups.add(current.toString());
        return String.join("#", groups);
    }
}
