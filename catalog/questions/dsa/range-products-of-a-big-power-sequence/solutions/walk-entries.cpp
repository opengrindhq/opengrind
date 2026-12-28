#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findProductsOfElements(vector<vector<long long>>& queries) {
        vector<int> answer;
        for (auto& q : queries) {
            long long start = q[0], end = q[1], mod = q[2];
            // Write out the big sequence one number at a time until the end position is reached.
            long long product = 1 % mod;
            long long position = 0;
            long long number = 1;
            while (position <= end) {
                long long rest = number; // the part of the number whose powers are still to be written
                while (rest > 0) {
                    long long entry = rest & -rest; // its smallest power
                    if (start <= position && position <= end) product = product * entry % mod;
                    position++;
                    rest -= entry;
                }
                number++;
            }
            answer.push_back((int)product);
        }
        return answer;
    }
};
