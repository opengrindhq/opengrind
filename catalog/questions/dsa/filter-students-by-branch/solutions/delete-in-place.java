class Solution {
    public List<String> filterBranch(String[] records) {
        List<String> kept = new ArrayList<>(Arrays.asList(records));
        int i = 0;
        while (i < kept.size()) {
            String[] parts = kept.get(i).split(",", -1);
            String sid = parts[0], name = parts[1], branch = parts[2];
            if (branch.equals("Foundry")) {
                kept.set(i, "ID: " + sid + ", Name: " + name + ", Branch: " + branch);
                i++;
            } else {
                int moved = kept.size() - i - 1;
                for (int j = i; j < i + moved; j++) {
                    kept.set(j, kept.get(j + 1));
                }
                kept.remove(kept.size() - 1);
            }
        }
        if (kept.isEmpty()) {
            kept.add("No students found in the Foundry branch.");
        }
        return kept;
    }
}
