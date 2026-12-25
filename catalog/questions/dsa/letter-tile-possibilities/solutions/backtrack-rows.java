class Solution {
    public int numTilePossibilities(String tiles) {
        Map<Character, Integer> left = new LinkedHashMap<>();
        for (char letter : tiles.toCharArray()) left.merge(letter, 1, Integer::sum);
        return extend(left, "");
    }

    // Count every row that starts with this prefix and is longer than it.
    private int extend(Map<Character, Integer> left, String prefix) {
        int total = 0;
        for (char letter : left.keySet()) {  // each letter once, however many tiles of it are left
            if (left.get(letter) > 0) {
                String row = prefix + letter;
                left.put(letter, left.get(letter) - 1);
                total += 1 + extend(left, row);
                left.put(letter, left.get(letter) + 1);  // put the tile back
            }
        }
        return total;
    }
}
