class Solution {
    public List<String> filterBranch(String[] records) {
        List<String> out = new ArrayList<>();
        for (String line : records) {
            String[] parts = line.split(",", -1);
            if (parts[2].equals("Foundry")) {
                out.add("ID: " + parts[0] + ", Name: " + parts[1] + ", Branch: " + parts[2]);
            }
        }
        if (out.isEmpty()) {
            out.add("No students found in the Foundry branch.");
        }
        return out;
    }
}
