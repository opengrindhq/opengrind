#include <algorithm>
#include <string>
#include <unordered_map>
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

    long long factorial(long long m) {
        long long result = 1;
        for (long long i = 2; i <= m; i++) result *= i;
        return result;
    }

    // How many different orders these digits have. Equal digits can trade places unseen.
    long long arrangements(const string& digits) {
        long long result = factorial(digits.size());
        for (char d = '0'; d <= '9'; d++) {
            result /= factorial(count(digits.begin(), digits.end(), d));
        }
        return result;
    }

public:
    long long countGoodIntegers(int n, int k) {
        unordered_map<string, long long> numbers;
        long long total = 0;
        for (const string& palindrome : kPalindromes(n, k)) {
            string digits = palindrome;
            sort(digits.begin(), digits.end());
            if (numbers.count(digits)) continue;
            long long orders = arrangements(digits);
            // Sorted digits start with their smallest. With a 0 fixed in front, the rest can take any order.
            long long zeroFirst = digits[0] == '0' ? arrangements(digits.substr(1)) : 0;
            numbers[digits] = orders - zeroFirst;
            total += numbers[digits];
        }
        return total;
    }
};
