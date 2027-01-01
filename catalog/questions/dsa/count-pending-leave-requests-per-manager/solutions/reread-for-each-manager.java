class Solution {
    public String[] countPending(String[] managers, String[] statuses) {
        Set<String> names = new TreeSet<>(Arrays.asList(managers));
        String[] answer = new String[names.size()];
        int k = 0;
        for (String name : names) {
            int pending = 0;
            for (int i = 0; i < managers.length; i++) {
                if (managers[i].equals(name) && statuses[i].equals("pending")) pending++;
            }
            answer[k++] = name + ":" + pending;
        }
        return answer;
    }
}
