class Solution {
    private record Entry(String name, long atoms) {}

    // Adds an entry to entries for every element name on one side, with its atoms.
    private static void readSide(String[] molecules, List<Entry> entries) {
        for (String molecule : molecules) {
            int i = 0;
            long coefficient = 0;
            while (i < molecule.length() && Character.isDigit(molecule.charAt(i))) {
                coefficient = coefficient * 10 + (molecule.charAt(i) - '0');
                i++;
            }
            if (coefficient == 0) coefficient = 1;  // no number in front means one molecule
            while (i < molecule.length()) {
                int start = i;
                i++;
                while (i < molecule.length() && Character.isLowerCase(molecule.charAt(i))) i++;
                String element = molecule.substring(start, i);
                long count = 0;
                while (i < molecule.length() && Character.isDigit(molecule.charAt(i))) {
                    count = count * 10 + (molecule.charAt(i) - '0');
                    i++;
                }
                if (count == 0) count = 1;  // no number after the name means one atom
                long atoms = coefficient * count;
                entries.add(new Entry(element, atoms));
            }
        }
    }

    private static long totalOf(String element, List<Entry> entries) {
        long total = 0;
        for (Entry entry : entries) {
            if (entry.name().equals(element)) total += entry.atoms();
        }
        return total;
    }

    public boolean isBalanced(String equation) {
        String compact = equation.replace(" ", "");
        int eq = compact.indexOf('=');
        String[] leftMolecules = compact.substring(0, eq).split("[+]", -1);
        String[] rightMolecules = compact.substring(eq + 1).split("[+]", -1);
        List<Entry> leftEntries = new ArrayList<>();
        List<Entry> rightEntries = new ArrayList<>();
        readSide(leftMolecules, leftEntries);
        readSide(rightMolecules, rightEntries);
        Set<String> elements = new LinkedHashSet<>();  // each name once
        for (Entry entry : leftEntries) elements.add(entry.name());
        for (Entry entry : rightEntries) elements.add(entry.name());
        for (String element : elements) {
            long leftTotal = totalOf(element, leftEntries);
            long rightTotal = totalOf(element, rightEntries);
            if (leftTotal != rightTotal) return false;
        }
        return true;
    }
}
