using System.Collections.Generic;

namespace SFA.DAS.Employer.Shared.UI.Configuration
{
    public static class MaRoutes
    {
        public static Dictionary<string, string> Accounts => new Dictionary<string, string>
        {
            { "AccountsTeamsView", "/accounts/{0}/teams/view" },
            { "Cookies", "/cookieConsent" },
            { "PrivacyV2", "/service/{0}/privacy" },
            { "AccessibilityStatement", "/service/accessibility-statement" },
            { "AccountsAgreements", "/accounts/{0}/agreements" },
            { "AboutYourAgreement", "/accounts/{0}/agreements/{1}/about-your-agreement" },
            { "AccountsFinance", "/accounts/{0}/finance" },
            { "AccountsSchemes", "/accounts/{0}/schemes" },
            { "ChangePasswordReturn", "/service/password/change" },
            { "ChangeEmailReturn", "/service/email/change" },
            { "Notifications", "/settings/notifications" },
            { "Accounts", "/service/accounts" },
            { "TermsOfUse", "/service/termsAndConditions/overview" },
            { "AccountsHome", "/accounts/{0}/teams" },
            { "RenameAccount", "/accounts/{0}/rename" },
            { "Privacy", "/service/privacy" },
            { "Help", "/service/help" },
            { "CookiesInAccount", "/accounts/{0}/cookieConsent" },
            { "CookiesInAccountDetails", "/accounts/{0}/cookieConsent/details" },
            { "CreateAccountTaskList", "/accounts/tasklist" },
            { "CreateAccountTaskListInAccount", "/accounts/{0}/tasklist" },
            { "CreateAccountProgressSaved", "/accounts/progress-saved" },
            { "CreateAccountProgressSavedInAccount", "/accounts/{0}/progress-saved" },
            { "CreateAccountAddProviderPermissionSuccess", "/accounts/{0}/training-provider-success" },
            { "CreateAccountSuccess", "/accounts/{0}/create/success" }
        };

        public static Dictionary<string, string> CommitmentsV2 => new Dictionary<string, string>
        {
            { "ApprenticesHome", "/{0}" },
            { "ApprenticeDetails", "/{0}/apprentices/{1}/details"}
        };

        public static Dictionary<string, string> Recruit => new Dictionary<string, string>
        {
            { "NotificationsManage", "/accounts/{0}/notifications-manage" },
            { "RecruitHome", "/accounts/{0}" }
        };

        public static Dictionary<string, string> Finance => new Dictionary<string, string>
        {
            { "AccountsFinance", "/accounts/{0}/finance" },
            { "TransferConnections", "/accounts/{0}/transfers/connections" }
        };

        public static Dictionary<string, string> Identity => new Dictionary<string, string>
        {
            { "ChangePassword", "/account/changepassword?clientId={0}&returnUrl={1}" },
            { "TermsAndConditions", "/TermsAndConditions" },
            { "ChangeEmailAddress", "/account/changeemail?clientId={0}&returnUrl={1}" }
        };

        public static Dictionary<string, string> EmployerProfile => new Dictionary<string, string>()
        {
            { "ChangeLoginDetails", "/accounts/{0}/user/change-sign-in-details" },
            { "ChangeLoginDetailsNoAccount", "/accounts/user/change-sign-in-details" },
            { "UpdateUserDetails", "/user/add-user-details" },
            { "EditUserDetails", "/user/edit-user-details" }
        };

        public static Dictionary<string, string> Apprenticeships => new Dictionary<string, string>()
        {
            { "ViewPendingPriceChange", "/employer/{0}/ChangeOfPrice/{1}/pending" },
            { "CreatePriceChange", "/employer/{0}/ChangeOfPrice/{1}" },
            { "ViewPendingStartDateChange", "/employer/{0}/ChangeOfStartDate/{1}/pending" },
            { "PaymentsFreeze", "/employer/{0}/PaymentsFreeze/{1}" },
            { "PaymentsUnfreeze", "/employer/{0}/PaymentsFreeze/{1}/unfreeze" }
        };

        public static Dictionary<string, string> RequestApprenticeshipTraining => new Dictionary<string, string>()
        {
            { "Dashboard", "/accounts/{0}/employer-requests/dashboard" },
            { "TrainingRequest", "/accounts/{0}/employer-requests/overview?standardId={1}&requestType=CourseDetail" },
        };
        
        public static Dictionary<string, string> Transfers => new Dictionary<string, string>()
        {
            { "Applications", "/accounts/{0}/applications" },
            { "Application", "/accounts/{0}/applications/{1}" },
            { "PledgeApplication", "/accounts/{0}/pledges/{1}/applications/{2}" }
        };

        public static Dictionary<string, string> Reservations => new Dictionary<string, string>()
        {
            { "Dashboard", "/accounts/{0}/reservations/manage" },
            { "ReservationsHome", "/accounts/{0}/reservations" },
            { "SelectForAssign", "/accounts/{0}/reservations/{1}/select?providerId={2}&transferSenderId={3}&encodedPledgeApplicationId={4}&apprenticeshipSessionKey={5}" },
            { "SelectBeforeProviderSelected", "/accounts/{0}/reservations/{1}/select?beforeProviderSelected=true&apprenticeshipSessionKey={2}" },
            { "SelectFromCohortDetails", "/accounts/{0}/reservations/{1}/select?cohortReference={2}&transferSenderId={3}&encodedPledgeApplicationId={4}" }
        };
    }
}