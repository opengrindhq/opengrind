class Solution {
    private String[] reqSkills;
    private List<List<String>> people;

    public int[] smallestSufficientTeam(String[] reqSkills, List<List<String>> people) {
        this.reqSkills = reqSkills;
        this.people = people;
        for (int size = 1; ; size++) {
            List<Integer> found = firstCover(0, size, new ArrayList<>(), new HashSet<>());
            if (found != null) {
                int[] out = new int[found.size()];
                for (int i = 0; i < out.length; i++) {
                    out[i] = found.get(i);
                }
                return out;
            }
        }
    }

    // Look for a group with `size` more people, taken from start onward, that leaves no skill missing.
    private List<Integer> firstCover(int start, int size, List<Integer> group, Set<String> known) {
        if (size == 0) {
            List<String> missing = new ArrayList<>();
            for (String s : reqSkills) {
                if (!known.contains(s)) {
                    missing.add(s);
                }
            }
            return missing.isEmpty() ? group : null;
        }
        for (int i = start; i < people.size(); i++) {
            List<Integer> bigger = new ArrayList<>(group);
            bigger.add(i);
            Set<String> together = new HashSet<>(known);
            together.addAll(people.get(i));
            List<Integer> found = firstCover(i + 1, size - 1, bigger, together);
            if (found != null) {
                return found;
            }
        }
        return null;
    }
}
