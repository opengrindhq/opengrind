#include <set>
#include <string>
using namespace std;

class Solution {
public:
    int commonDigit(int a, int b, int c) {
        set<char> sa = digitSet(a), sb = digitSet(b), sc = digitSet(c);
        for (char ch : sa) {
            if (sb.count(ch) && sc.count(ch)) return ch - '0';
        }
        return -1;
    }

private:
    static set<char> digitSet(int n) {
        set<char> s;
        for (char ch : to_string(n)) s.insert(ch);
        return s;
    }
};
