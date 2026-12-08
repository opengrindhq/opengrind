class Solution {
    public int commonDigit(int a, int b, int c) {
        Set<Character> shared = digitSet(a);
        shared.retainAll(digitSet(b));
        shared.retainAll(digitSet(c));
        if (shared.isEmpty()) return -1;
        return shared.iterator().next() - '0';
    }

    private static Set<Character> digitSet(int n) {
        Set<Character> s = new HashSet<>();
        for (char ch : String.valueOf(n).toCharArray()) s.add(ch);
        return s;
    }
}
