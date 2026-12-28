#include <vector>
using namespace std;

class Solution {
public:
    int xorSumOfAndPairs(vector<int>& arr1, vector<int>& arr2) {
        int first = 0, second = 0;
        for (int a : arr1) first ^= a;
        for (int b : arr2) second ^= b;
        // A bit is left in a total when an odd number of its array has it. The answer needs both counts odd.
        int answer = first & second;
        return answer;
    }
};
