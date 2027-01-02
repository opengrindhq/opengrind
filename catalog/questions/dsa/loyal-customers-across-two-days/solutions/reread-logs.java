class Solution {
    public List<Integer> loyalCustomers(int[] firstCustomers, int[] firstPages, int[] secondCustomers, int[] secondPages) {
        List<Integer> result = new ArrayList<>();
        Set<Integer> customers = new HashSet<>();
        for (int customer : firstCustomers) customers.add(customer);
        for (int customer : customers) {
            Set<Integer> pages = new HashSet<>();
            boolean onDayTwo = false;
            for (int i = 0; i < firstCustomers.length; i++) {
                if (firstCustomers[i] == customer) pages.add(firstPages[i]);
            }
            for (int i = 0; i < secondCustomers.length; i++) {
                if (secondCustomers[i] == customer) {
                    pages.add(secondPages[i]);
                    onDayTwo = true;
                }
            }
            if (onDayTwo && pages.size() >= 2) result.add(customer);
        }
        return result;
    }
}
