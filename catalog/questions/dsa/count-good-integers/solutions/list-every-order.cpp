#include <algorithm>
#include <set>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
    // Every n-digit palindrome divisible by k. The first half decides the rest.
    vector<string> kPalindromes(int n, int k) {
        int half = (n + 1) / 2;
        int low = 1;
        for (int i = 1; i < half; i++) low *= 10;
        vector<string> found;
        for (int first = low; first < low * 10; first++) {
            string s = to_string(first);
            string back = s.substr(0, n / 2);
            reverse(back.begin(), back.end());
            string palindrome = s + back;
            if (stoll(palindrome) % k == 0) found.push_back(palindrome);
        }
        return found;
    }

    // Each different order of the digits, once: put the next digit into every gap.
    set<string> everyOrder(const string& digits) {
        set<string> orders = {""};
        for (char d : digits) {
            set<string> longer;
            for (const string& order : orders) {
                for (size_t gap = 0; gap <= order.size(); gap++) {
                    longer.insert(order.substr(0, gap) + d + order.substr(gap));
                }
            }
            orders = longer;
        }
        return orders;
    }

public:
    long long countGoodIntegers(int n, int k) {
        unordered_set<string> good;
        for (const string& palindrome : kPalindromes(n, k)) {
            for (const string& order : everyOrder(palindrome)) {
                if (order[0] != '0') good.insert(order);
            }
        }
        return (long long)good.size();
    }
};
