class Solution {
    public List<String> findAllConcatenatedWordsInADict(String[] words) {
        Set<String> pool = new HashSet<>(Arrays.asList(words));
        List<String> result = new ArrayList<>();
        for (String w : words) {
            if (canBuild(w, w, pool)) result.add(w);
        }
        return result;
    }

    // Can rest be cut into listed words, none of them whole itself?
    private boolean canBuild(String rest, String whole, Set<String> pool) {
        if (rest.isEmpty()) return true;
        for (int end = 1; end <= rest.length(); end++) {
            String piece = rest.substring(0, end);
            if (!piece.equals(whole) && pool.contains(piece) && canBuild(rest.substring(end), whole, pool)) {
                return true;
            }
        }
        return false;
    }
}
