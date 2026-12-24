class Solution {
    private int findShift(String source, String target) {
        if (source.length() != target.length()) return -1;
        for (int shift = 0; shift < 26; shift++) {
            boolean matches = true;
            for (int i = 0; i < source.length() && matches; i++) {
                matches = (source.charAt(i) - 'a' + shift) % 26 == target.charAt(i) - 'a';
            }
            if (matches) return shift;
        }
        return -1; // no shift turns source into target
    }

    public List<List<String>> groupShifted(String[] strings) {
        List<List<String>> groups = new ArrayList<>();
        for (String word : strings) {
            boolean placed = false;
            for (List<String> group : groups) {
                int shift = findShift(group.get(0), word);
                if (shift >= 0) {
                    group.add(word);
                    placed = true;
                    break;
                }
            }
            if (!placed) groups.add(new ArrayList<>(List.of(word)));
        }
        return groups;
    }
}
