class Solution {
    private static Map<String, Long> sideCounts(String side) {
        Map<String, Long> counts = new HashMap<>();
        for (String molecule : side.split("[+]", -1)) {
            int i = 0;
            long coefficient = 0;
            while (i < molecule.length() && Character.isDigit(molecule.charAt(i))) {
                coefficient = coefficient * 10 + (molecule.charAt(i) - '0');
                i++;
            }
            if (coefficient == 0) coefficient = 1;
            while (i < molecule.length()) {
                StringBuilder element = new StringBuilder();
                element.append(molecule.charAt(i++));
                while (i < molecule.length() && Character.isLowerCase(molecule.charAt(i))) {
                    element.append(molecule.charAt(i++));
                }
                long count = 0;
                while (i < molecule.length() && Character.isDigit(molecule.charAt(i))) {
                    count = count * 10 + (molecule.charAt(i) - '0');
                    i++;
                }
                if (count == 0) count = 1;
                counts.merge(element.toString(), coefficient * count, Long::sum);
            }
        }
        return counts;
    }

    public boolean isBalanced(String equation) {
        String compact = equation.replace(" ", "");
        int eq = compact.indexOf('=');
        return sideCounts(compact.substring(0, eq)).equals(sideCounts(compact.substring(eq + 1)));
    }
}
