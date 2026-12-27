class Solution {
    public List<String> getFolderNames(String[] names) {
        Set<String> taken = new HashSet<>();
        List<String> result = new ArrayList<>();
        for (String name : names) {
            if (!taken.contains(name)) {
                taken.add(name);
                result.add(name);
                continue;
            }
            int k = 1;
            String candidate = name + "(" + k + ")";
            while (taken.contains(candidate)) {
                k++;
                candidate = name + "(" + k + ")";
            }
            taken.add(candidate);
            result.add(candidate);
        }
        return result;
    }
}
