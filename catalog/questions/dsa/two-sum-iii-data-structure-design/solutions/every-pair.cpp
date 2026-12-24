#include <vector>
using namespace std;

class TwoSum {
    vector<int> numbers;

public:
    TwoSum() {}

    void add(int number) {
        numbers.push_back(number);
    }

    bool find(int value) {
        int n = numbers.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int total = numbers[i] + numbers[j];
                if (total == value) return true;
            }
        }
        return false;
    }
};
