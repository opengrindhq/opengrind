#include <unordered_map>
#include <vector>
using namespace std;

class Cashier {
    int n;
    int discount;
    int served = 0;
    unordered_map<int, int> price;  // product ID -> price

public:
    Cashier(int n, int discount, vector<int>& products, vector<int>& prices) : n(n), discount(discount) {
        for (size_t i = 0; i < products.size(); ++i) price[products[i]] = prices[i];
    }

    double getBill(vector<int>& product, vector<int>& amount) {
        ++served;  // count this customer first, so the first one is number 1
        double bill = 0;
        for (size_t j = 0; j < product.size(); ++j) {
            int unit = price[product[j]];
            int cost = unit * amount[j];
            bill += cost;
        }
        int remainder = served % n;
        if (remainder == 0) {  // served is n, 2n, 3n, ...
            int share = 100 - discount;  // the percent still paid
            return bill * share / 100;
        }
        return bill;
    }
};
