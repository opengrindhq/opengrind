class Solution {
    public long distinctNames(String[] ideas) {
        // Try every ordered pair and check both swapped words against the list.
        Set<String> names = new HashSet<>(Arrays.asList(ideas));
        long count = 0;
        for (int i = 0; i < ideas.length; i++) {
            for (int j = 0; j < ideas.length; j++) {
                if (i == j) {
                    continue;
                }
                String a = ideas[i];
                String b = ideas[j];
                String swappedA = b.charAt(0) + a.substring(1);
                String swappedB = a.charAt(0) + b.substring(1);
                if (!names.contains(swappedA) && !names.contains(swappedB)) {
                    count++;
                }
            }
        }
        return count;
    }
}
