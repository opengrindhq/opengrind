#include <algorithm>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long arrangements(const vector<int>& counts) {
        long long fact[11];
        fact[0] = 1;
        for (int i = 1; i <= 10; i++) fact[i] = fact[i - 1] * i;
        int total = 0;
        for (int c : counts) total += c;
        long long result = fact[total];
        for (int c : counts) result /= fact[c];
        return result;
    }

    long long countGoodIntegers(int n, int k) {
        int half = (n + 1) / 2;
        int low = 1;
        for (int i = 1; i < half; i++) low *= 10;
        int high = low * 10;
        set<vector<int>> patterns;
        for (int first = low; first < high; first++) {
            string s = to_string(first);
            string head = (n % 2 == 1) ? s.substr(0, s.size() - 1) : s;
            reverse(head.begin(), head.end());
            string palindrome = s + head;
            if (stoll(palindrome) % k == 0) {
                vector<int> counts(10, 0);
                for (char ch : palindrome) counts[ch - '0']++;
                patterns.insert(counts);
            }
        }
        long long total = 0;
        for (vector<int> counts : patterns) {
            total += arrangements(counts);
            if (counts[0] > 0) {
                counts[0]--;
                total -= arrangements(counts);
            }
        }
        return total;
    }
};
