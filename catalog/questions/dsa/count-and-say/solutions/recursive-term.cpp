class Solution {
public:
    string countAndSay(int n) {
        if (n == 1) return "1";
        string before = countAndSay(n - 1);
        string nextTerm;
        size_t end = 0;
        while (end < before.size()) {
            // The next run starts where the last one stopped.
            size_t start = end;
            char digit = before[start];
            while (end < before.size() && before[end] == digit) end++;
            size_t length = end - start;
            nextTerm += to_string(length);
            nextTerm += digit;
        }
        return nextTerm;
    }
};
