class Solution {
    public List<String> generatePalindromes(String s) {
        TreeSet<String> found = new TreeSet<>();
        walk(s, "", found);
        return new ArrayList<>(found);
    }

    private void walk(String rest, String chosen, TreeSet<String> found) {
        if (rest.isEmpty()) {
            String backwards = new StringBuilder(chosen).reverse().toString();
            if (chosen.equals(backwards)) found.add(chosen);
            return;
        }
        for (int i = 0; i < rest.length(); i++) {
            walk(rest.substring(0, i) + rest.substring(i + 1), chosen + rest.charAt(i), found);
        }
    }
}
