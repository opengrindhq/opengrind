class Solution {
    public boolean pyramidTransition(String bottom, String[] allowed) {
        Map<String, List<Character>> tops = new HashMap<>();
        for (String pattern : allowed) {
            tops.computeIfAbsent(pattern.substring(0, 2), k -> new ArrayList<>()).add(pattern.charAt(2));
        }
        return canFinish(bottom, tops);
    }

    // Can this row be built up to a single block?
    private boolean canFinish(String row, Map<String, List<Character>> tops) {
        if (row.length() == 1) return true;
        return buildAbove(row, 0, new StringBuilder(), tops);
    }

    // Chooses the block for each pair of the row in turn, then checks the row that results.
    private boolean buildAbove(String row, int i, StringBuilder above, Map<String, List<Character>> tops) {
        if (i == row.length() - 1) return canFinish(above.toString(), tops);
        for (char top : tops.getOrDefault(row.substring(i, i + 2), Collections.emptyList())) {
            above.append(top);
            boolean ok = buildAbove(row, i + 1, above, tops);
            above.deleteCharAt(above.length() - 1);
            if (ok) return true;
        }
        return false;
    }
}
