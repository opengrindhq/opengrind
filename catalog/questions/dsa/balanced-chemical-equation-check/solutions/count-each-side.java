class Solution {
    // Adds the atoms of every molecule on one side to that side's totals.
    private static void addSide(String[] molecules, Map<String, Long> totals) {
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
                totals.merge(element, atoms, Long::sum);
            }
        }
    }

    public boolean isBalanced(String equation) {
        String compact = equation.replace(" ", "");
        int eq = compact.indexOf('=');
        String[] leftMolecules = compact.substring(0, eq).split("[+]", -1);
        String[] rightMolecules = compact.substring(eq + 1).split("[+]", -1);
        Map<String, Long> leftTotals = new HashMap<>();
        Map<String, Long> rightTotals = new HashMap<>();
        addSide(leftMolecules, leftTotals);
        addSide(rightMolecules, rightTotals);
        return leftTotals.equals(rightTotals);
    }
}
