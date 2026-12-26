// C++ has no whole number of any size, so this small one stands in for it:
// blocks of nine decimal digits, the lowest block first.
struct BigNumber {
    static constexpr long long BASE = 1000000000;
    vector<long long> blocks{0};

    BigNumber times(const BigNumber& other) const {
        BigNumber out;
        out.blocks.assign(blocks.size() + other.blocks.size(), 0);
        for (size_t i = 0; i < blocks.size(); i++) {
            long long carry = 0;
            for (size_t j = 0; j < other.blocks.size(); j++) {
                long long total = out.blocks[i + j] + blocks[i] * other.blocks[j] + carry;
                out.blocks[i + j] = total % BASE;
                carry = total / BASE;
            }
            out.blocks[i + other.blocks.size()] = carry;
        }
        while (out.blocks.size() > 1 && out.blocks.back() == 0) out.blocks.pop_back();
        return out;
    }

    // This number times ten, plus one digit.
    void append(int digit) {
        long long carry = digit;
        for (long long& block : blocks) {
            long long total = block * 10 + carry;
            block = total % BASE;
            carry = total / BASE;
        }
        if (carry) blocks.push_back(carry);
    }

    string text() const {
        string out = to_string(blocks.back());
        for (int k = (int)blocks.size() - 2; k >= 0; k--) {
            string block = to_string(blocks[k]);
            out += string(9 - block.size(), '0') + block;
        }
        return out;
    }
};

class Solution {
public:
    ListNode* multiplyLists(ListNode* first, ListNode* second) {
        BigNumber a;
        while (first) {
            a.append(first->val);
            first = first->next;
        }
        BigNumber b;
        while (second) {
            b.append(second->val);
            second = second->next;
        }
        string digits = a.times(b).text();
        ListNode* head = nullptr;
        for (int k = (int)digits.size() - 1; k >= 0; k--) {
            ListNode* node = new ListNode(digits[k] - '0');
            node->next = head;
            head = node;
        }
        return head;
    }
};
