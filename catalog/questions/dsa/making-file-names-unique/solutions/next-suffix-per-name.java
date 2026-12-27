class Solution {
    public List<String> getFolderNames(String[] names) {
        Set<String> taken = new HashSet<>();
        Map<String, Integer> nextK = new HashMap<>();  // the next suffix to try for each base name
        List<String> result = new ArrayList<>();
        for (String name : names) {
            if (!taken.contains(name)) {
                taken.add(name);
                result.add(name);
                continue;
            }
            int start = nextK.getOrDefault(name, 1);
            int k = start;
            String candidate = name + "(" + k + ")";
            while (taken.contains(candidate)) {
                k++;
                candidate = name + "(" + k + ")";
            }
            nextK.put(name, k + 1);
            taken.add(candidate);
            result.add(candidate);
        }
        return result;
    }
}
