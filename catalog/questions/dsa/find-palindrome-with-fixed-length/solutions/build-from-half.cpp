#include <string>
#include <vector>
using namespace std;

class Solution {
    long long mirror(long long half, int intLength) {
        string front = to_string(half);
        string back(front.rbegin(), front.rend());
        // An odd length has one middle digit, and front already holds it.
        if (intLength % 2 == 1) back = back.substr(1);
        string whole = front + back;
        return stoll(whole);
    }

public:
    vector<long long> kthPalindrome(vector<int>& queries, int intLength) {
        int halfLen = (intLength + 1) / 2;
        long long smallestHalf = 1;
        for (int i = 1; i < halfLen; i++) smallestHalf *= 10;
        long long count = 9 * smallestHalf;  // one palindrome for each half from smallestHalf up
        vector<long long> answer;
        answer.reserve(queries.size());
        for (int k : queries) {
            if (k > count) {
                answer.push_back(-1);
            } else {
                long long half = smallestHalf + k - 1;
                long long palindrome = mirror(half, intLength);
                answer.push_back(palindrome);
            }
        }
        return answer;
    }
};
