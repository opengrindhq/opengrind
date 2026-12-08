class Solution {
    public boolean pyramidTransition(String bottom, String[] allowed) {
        Map<String, List<Character>> tops = new HashMap<>();
        for (String pattern : allowed) {
            tops.computeIfAbsent(pattern.substring(0, 2), k -> new ArrayList<>()).add(pattern.charAt(2));
        }
        return canFinish(bottom, tops, new HashMap<>());
    }

    private boolean canFinish(String row, Map<String, List<Character>> tops, Map<String, Boolean> memo) {
        if (row.length() == 1) return true;
        Boolean known = memo.get(row);
        if (known != null) return known;
        boolean result = buildAbove(row, 0, new StringBuilder(), tops, memo);
        memo.put(row, result);
        return result;
    }

    // Chooses the block for each pair of the row in turn, then checks the row that results.
    private boolean buildAbove(String row, int i, StringBuilder above,
                               Map<String, List<Character>> tops, Map<String, Boolean> memo) {
        if (i == row.length() - 1) return canFinish(above.toString(), tops, memo);
        for (char top : tops.getOrDefault(row.substring(i, i + 2), Collections.emptyList())) {
            above.append(top);
            boolean ok = buildAbove(row, i + 1, above, tops, memo);
            above.deleteCharAt(above.length() - 1);
            if (ok) return true;
        }
        return false;
    }
}
