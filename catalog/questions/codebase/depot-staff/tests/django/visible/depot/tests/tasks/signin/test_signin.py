"""Signing up, signing in and staff accounts over HTTP, against the seed data in the README. Every password there is
the role's: customer-pass-1, picker-pass-1, manager-pass-1, admin-pass-1. June Park (user 5) is a customer. The clock
is fixed at Monday 15 March 2027, 09:00 UTC. The last tests here cover POST /api/admin/users."""
from depot.tests.tasks.signin.helpers import SigninTestCase


class SigninTest(SigninTestCase):

    def test_a_login_lasts_eight_hours(self):
        response = self.login_as("june.park@mail.test", "customer-pass-1")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["expiresAt"], "2027-03-15T17:00:00Z")

    def test_a_request_without_a_token_must_sign_in(self):
        response = self.get_as(None, "/api/me")
        self.assertEqual(response.status_code, 401)
        self.assertEqual(response.json()["error"], "authentication required")

    def test_a_customer_who_signs_up_with_capitals_can_sign_in(self):
        self.assertEqual(self.register(self.account("Kim.Lowe@Mail.test", "kettle-and-tea", "Kim Lowe")).status_code, 201)
        self.assertEqual(self.login_as("Kim.Lowe@Mail.test", "kettle-and-tea").status_code, 200)

    def test_a_signed_in_customer_reads_their_profile(self):
        response = self.get_as(self.login("june.park@mail.test", "customer-pass-1"), "/api/me")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["userId"], 5)
        self.assertEqual(response.json()["fullName"], "June Park")
        self.assertEqual(response.json()["role"], "CUSTOMER")

    def test_a_wrong_password_is_refused(self):
        response = self.login_as("june.park@mail.test", "not-her-password")
        self.assertEqual(response.status_code, 401)
        self.assertEqual(response.json()["error"], "invalid email or password")

    def test_a_customer_cannot_open_the_reports(self):
        token = self.login("june.park@mail.test", "customer-pass-1")
        self.assertEqual(self.get_as(token, "/api/reports/low-stock").status_code, 403)

    def test_an_admin_adds_a_picker(self):
        response = self.post_as(self.admin(), "/api/admin/users",
                                self.account("ravi.shah@depot.test", "picker-pass-2", "Ravi Shah", "PICKER"))
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["email"], "ravi.shah@depot.test")
        self.assertEqual(response.json()["fullName"], "Ravi Shah")
        self.assertEqual(response.json()["role"], "PICKER")

    def test_a_new_picker_can_sign_in(self):
        created = self.post_as(self.admin(), "/api/admin/users",
                               self.account("ravi.shah@depot.test", "picker-pass-2", "Ravi Shah", "PICKER"))
        self.assertEqual(created.status_code, 201)
        response = self.login_as("ravi.shah@depot.test", "picker-pass-2")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["role"], "PICKER")

    def test_a_customer_account_cannot_be_made_here(self):
        response = self.post_as(self.admin(), "/api/admin/users",
                                self.account("ravi.shah@mail.test", "customer-pass-2", "Ravi Shah", "CUSTOMER"))
        self.assertEqual(response.status_code, 400)

    def test_a_staff_email_already_taken_is_a_conflict(self):
        response = self.post_as(self.admin(), "/api/admin/users",
                                self.account("june.park@mail.test", "picker-pass-2", "June Park", "PICKER"))
        self.assertEqual(response.status_code, 409)

    def test_a_manager_cannot_add_staff(self):
        response = self.post_as(self.login("owen.price@depot.test", "manager-pass-1"), "/api/admin/users",
                                self.account("ravi.shah@depot.test", "picker-pass-2", "Ravi Shah", "PICKER"))
        self.assertEqual(response.status_code, 403)

    def test_a_staff_password_needs_eight_characters(self):
        response = self.post_as(self.admin(), "/api/admin/users",
                                self.account("ravi.shah@depot.test", "short", "Ravi Shah", "PICKER"))
        self.assertEqual(response.status_code, 400)
